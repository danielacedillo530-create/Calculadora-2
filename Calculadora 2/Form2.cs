using System;
using System.Windows.Forms;

int num1 = int.Parse(TextNum1.Text);
int num2 = int.Parse(TextNum2.Text);
int suma = num1 + num2;
MessageBox.Show("El resultado de la suma es " + suma);

		}

		private void BtnResta_Click(object sender, EventArgs e)
{
    int Num1 = int.Parse(TextNum1.Text);
    int Num2 = int.Parse(TextNum2.Text);
    int resta = num1 - num2;
    MessageBox.Show("El resultado de la resta es " + resta);


}

private void BtnDiv_Click(object sender, EventArgs e)
{
    float Num1 = float.Parse(TextNum1.Text);
    float Num2 = float.Parse(TextNum2.Text);

    if (Num2 > 0)
    {
        float division = Num1 / Num2;
        MessageBox.Show("El resultado es" + division);
    }
    else
    {
        MessageBox.Show(" La definicion es indefinida ");
    }
}
	}
}


