package com.example.practica2

import android.os.Bundle
import android.widget.*
import androidx.appcompat.app.AppCompatActivity

class MainActivity : AppCompatActivity() {

    private lateinit var notas: ArrayList<String>
    private lateinit var adaptador: ArrayAdapter<String>

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        val editTextNota = findViewById<EditText>(R.id.editTextNote)
        val buttonAgregar = findViewById<Button>(R.id.buttonAdd)
        val listViewNotas = findViewById<ListView>(R.id.listViewNotes)

        notas = arrayListOf()
        adaptador = ArrayAdapter(this, android.R.layout.simple_list_item_1, notas)
        listViewNotas.adapter = adaptador

        buttonAgregar.setOnClickListener {
            val nota = editTextNota.text.toString()
            if (nota.isNotEmpty()) {
                notas.add(nota)
                adaptador.notifyDataSetChanged()
                editTextNota.text.clear()
            } else {
                Toast.makeText(this, "La nota está vacía", Toast.LENGTH_SHORT).show()
            }
        }

        listViewNotas.setOnItemLongClickListener { _, _, posicion, _ ->
            notas.removeAt(posicion)
            adaptador.notifyDataSetChanged()
            true
        }
    }
}
