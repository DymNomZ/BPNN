using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Backprop;

namespace BPNN
{
    public partial class Form1 : Form
    {
        NeuralNet neuralNet;
        int epochsCount = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void CreateBPNN(object sender, EventArgs e)
        {
            int num;
            if (!int.TryParse(hNeuronsTB.Text, out num))
            {
                MessageBox.Show("Must enter a number");
                return;
            }

            if (num < 1)
            {
                MessageBox.Show("Must be at least 1");
                return;
            }

            neuralNet = new NeuralNet(4, num, 1);
        }

        private void TrainModel(object sender, EventArgs e)
        {
            if(neuralNet == null)
            {
                MessageBox.Show("Create model first");
                return;
            }

            bool isAccepted = false;

            while(!isAccepted)
            {
                epochsCount++;
                for (int a = 0; a <= 1; a++)
                {
                    for (int b = 0; b <= 1; b++)
                    {
                        for (int c = 0; c <= 1; c++)
                        {
                            for (int d = 0; d <= 1; d++)
                            {
                                neuralNet.setInputs(0, a);
                                neuralNet.setInputs(1, b);
                                neuralNet.setInputs(2, c);
                                neuralNet.setInputs(3, d);
                                double desiredOutput = a == 1 && b == 1 && c == 1 && d == 1 ? 1.0 : 0.0;

                                neuralNet.setDesiredOutput(0, desiredOutput);
                                neuralNet.learn();

                                neuralNet.run();
                                if (Math.Abs(neuralNet.getOuputData(0) - desiredOutput) < 0.1)
                                {
                                    isAccepted = true;
                                    epochsPassed.Text = "" + epochsCount;
                                }
                                else
                                {
                                    isAccepted = false;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void TestModel(object sender, EventArgs e)
        {
            if (neuralNet == null)
            {
                MessageBox.Show("Create model first");
                return;
            }

            double a, b, c, d;

            try
            {
                a = Convert.ToDouble(textBox1.Text);
                b = Convert.ToDouble(textBox2.Text);
                c = Convert.ToDouble(textBox3.Text);
                d = Convert.ToDouble(textBox4.Text);

                if (a < 0 || b < 0 || c < 0 || d < 0 || a > 1 || b > 1 || c > 1 || d > 1)
                {
                    MessageBox.Show("Must be either 0 or 1 for each input");
                    return;
                }

                neuralNet.setInputs(0, a);
                neuralNet.setInputs(1, b);
                neuralNet.setInputs(2, c);
                neuralNet.setInputs(3, d);
                neuralNet.run();

                outputTB.Text = "" + neuralNet.getOuputData(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Must be either 0 or 1 for each input");
            }
        }
    }
}
