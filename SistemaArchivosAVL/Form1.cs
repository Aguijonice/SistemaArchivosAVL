namespace SistemaArchivosAVL
{
    public partial class Form1 : Form
    {
        private ArbolAVLSistemaArchivos arbol;
        private TreeView treeViewArchivos;
        private TextBox txtNombre;
        private ComboBox cmbTipo;
        private Button btnAgregar;
        private Button btnBuscar;
        private TextBox txtBuscar;
        private Button btnPreorden;
        private Button btnPostorden;
        private ListBox lstRecorrido;
        private TextBox txtRuta;
        private Label lblContador;

        public Form1()
        {
            // Configuración básica del formulario
            this.Text = "Sistema de Archivos Jerárquico - Árbol AVL";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Crear controles
            CrearControles();

            // Inicializar el árbol y cargar ejemplo
            arbol = new ArbolAVLSistemaArchivos();
            InicializarArbolEjemplo();
        }

        private void CrearControles()
        {
            // TreeView
            treeViewArchivos = new TreeView();
            treeViewArchivos.Location = new Point(20, 20);
            treeViewArchivos.Size = new Size(400, 400);
            this.Controls.Add(treeViewArchivos);

            // Label y TextBox para nombre
            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(450, 30);
            lblNombre.Size = new Size(80, 20);
            this.Controls.Add(lblNombre);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(530, 30);
            txtNombre.Size = new Size(200, 20);
            this.Controls.Add(txtNombre);

            // Label y ComboBox para tipo
            Label lblTipo = new Label();
            lblTipo.Text = "Tipo:";
            lblTipo.Location = new Point(450, 60);
            lblTipo.Size = new Size(80, 20);
            this.Controls.Add(lblTipo);

            cmbTipo = new ComboBox();
            cmbTipo.Location = new Point(530, 60);
            cmbTipo.Size = new Size(200, 20);
            cmbTipo.Items.Add("Carpeta");
            cmbTipo.Items.Add("Archivo");
            cmbTipo.SelectedIndex = 0;
            this.Controls.Add(cmbTipo);

            // Botón Agregar
            btnAgregar = new Button();
            btnAgregar.Text = "Agregar Nodo";
            btnAgregar.Location = new Point(450, 90);
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.Click += BtnAgregar_Click;
            this.Controls.Add(btnAgregar);

            // Label y TextBox para búsqueda
            Label lblBuscar = new Label();
            lblBuscar.Text = "Buscar:";
            lblBuscar.Location = new Point(450, 140);
            lblBuscar.Size = new Size(80, 20);
            this.Controls.Add(lblBuscar);

            txtBuscar = new TextBox();
            txtBuscar.Location = new Point(530, 140);
            txtBuscar.Size = new Size(150, 20);
            this.Controls.Add(txtBuscar);

            // Botón Buscar
            btnBuscar = new Button();
            btnBuscar.Text = "Buscar";
            btnBuscar.Location = new Point(690, 140);
            btnBuscar.Size = new Size(60, 20);
            btnBuscar.Click += BtnBuscar_Click;
            this.Controls.Add(btnBuscar);

            // Botones de recorrido
            btnPreorden = new Button();
            btnPreorden.Text = "Preorden";
            btnPreorden.Location = new Point(450, 180);
            btnPreorden.Size = new Size(120, 30);
            btnPreorden.Click += BtnPreorden_Click;
            this.Controls.Add(btnPreorden);

            btnPostorden = new Button();
            btnPostorden.Text = "Postorden";
            btnPostorden.Location = new Point(580, 180);
            btnPostorden.Size = new Size(120, 30);
            btnPostorden.Click += BtnPostorden_Click;
            this.Controls.Add(btnPostorden);

            // ListBox para resultados
            lstRecorrido = new ListBox();
            lstRecorrido.Location = new Point(450, 220);
            lstRecorrido.Size = new Size(400, 100);
            this.Controls.Add(lstRecorrido);

            // Label y TextBox para ruta
            Label lblRuta = new Label();
            lblRuta.Text = "Ruta Actual:";
            lblRuta.Location = new Point(450, 340);
            lblRuta.Size = new Size(80, 20);
            this.Controls.Add(lblRuta);

            txtRuta = new TextBox();
            txtRuta.Location = new Point(530, 340);
            txtRuta.Size = new Size(320, 20);
            txtRuta.ReadOnly = true;
            this.Controls.Add(txtRuta);

            // Label para contador
            lblContador = new Label();
            lblContador.Text = "Total nodos: 0";
            lblContador.Location = new Point(450, 370);
            lblContador.Size = new Size(200, 20);
            this.Controls.Add(lblContador);

            // Evento para el TreeView
            treeViewArchivos.AfterSelect += TreeViewArchivos_AfterSelect;
        }

        private void InicializarArbolEjemplo()
        {
            // Crear estructura de ejemplo
            arbol.Insertar("root", TipoNodo.Carpeta);

            NodoArchivo root = arbol.Buscar("root");
            arbol.Insertar("documentos", TipoNodo.Carpeta, root);
            arbol.Insertar("fotos", TipoNodo.Carpeta, root);
            arbol.Insertar("sistema", TipoNodo.Carpeta, root);

            NodoArchivo documentos = arbol.Buscar("documentos");
            arbol.Insertar("cv.docx", TipoNodo.Archivo, documentos);
            arbol.Insertar("tesis.pdf", TipoNodo.Archivo, documentos);

            NodoArchivo fotos = arbol.Buscar("fotos");
            arbol.Insertar("vacaciones", TipoNodo.Carpeta, fotos);
            arbol.Insertar("playa.jpg", TipoNodo.Archivo, fotos);
            arbol.Insertar("montaña.jpg", TipoNodo.Archivo, fotos);
            arbol.Insertar("perfil.jpg", TipoNodo.Archivo, fotos);

            NodoArchivo sistema = arbol.Buscar("sistema");
            arbol.Insertar("config.sys", TipoNodo.Archivo, sistema);

            ActualizarTreeView();

        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre válido");
                return;
            }

            try
            {
                NodoArchivo padreSeleccionado = treeViewArchivos.SelectedNode?.Tag as NodoArchivo;
                TipoNodo tipo = cmbTipo.SelectedIndex == 0 ? TipoNodo.Carpeta : TipoNodo.Archivo;

                arbol.Insertar(txtNombre.Text, tipo, padreSeleccionado);

                ActualizarTreeView();

                txtNombre.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                MessageBox.Show("Ingrese un término de búsqueda");
                return;
            }

            NodoArchivo resultado = arbol.Buscar(txtBuscar.Text);
            if (resultado != null)
            {
                txtRuta.Text = arbol.ObtenerRutaAbsoluta(resultado);
                MessageBox.Show($"Nodo encontrado: {resultado.Nombre}\nRuta: {txtRuta.Text}");
            }
            else
            {
                MessageBox.Show("Nodo no encontrado");
            }
        }

        private void BtnPreorden_Click(object sender, EventArgs e)
        {
            lstRecorrido.Items.Clear();
            List<string> recorrido = arbol.RecorridoPreorden();
            lstRecorrido.Items.Add("=== RECORRIDO PREORDEN ===");
            foreach (string item in recorrido)
            {
                lstRecorrido.Items.Add(item);
            }
        }

        private void BtnPostorden_Click(object sender, EventArgs e)
        {
            lstRecorrido.Items.Clear();
            List<string> recorrido = arbol.RecorridoPostorden();
            lstRecorrido.Items.Add("=== RECORRIDO POSTORDEN ===");
            foreach (string item in recorrido)
            {
                lstRecorrido.Items.Add(item);
            }
        }

        private void TreeViewArchivos_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is NodoArchivo nodo)
            {
                txtRuta.Text = arbol.ObtenerRutaAbsoluta(nodo);
            }
        }

        private void ActualizarTreeView()
        {
            treeViewArchivos.Nodes.Clear();

            if (arbol.Raiz != null)
            {
                ActualizarTreeViewRec(arbol.Raiz, null);
            }

            treeViewArchivos.ExpandAll();
        }

        // ✅ MÉTODO CORREGIDO - SIN RECURSIÓN INFINITA
        private void ActualizarTreeViewRec(NodoArchivo nodo, TreeNode treeNodePadre)
        {
            if (nodo == null) return;

            TreeNode newNode;
            if (treeNodePadre == null)
            {
                newNode = treeViewArchivos.Nodes.Add(nodo.ToString());
            }
            else
            {
                newNode = treeNodePadre.Nodes.Add(nodo.ToString());
            }
            newNode.Tag = nodo;

            // ✅ SOLO agregar hijos de contención, NO los nodos AVL
            foreach (NodoArchivo hijo in nodo.Hijos)
            {
                ActualizarTreeViewRec(hijo, newNode);
            }

            // ❌ ELIMINAR estas líneas que causan recursión infinita:
            // ActualizarTreeViewRec(nodo.Izquierdo, newNode);
            // ActualizarTreeViewRec(nodo.Derecho, newNode);
        }
    }
}