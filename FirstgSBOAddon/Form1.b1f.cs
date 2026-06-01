using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Xml;

namespace FirstgSBOAddon
{
    [FormAttribute("FirstgSBOAddon.Form1", "Form1.b1f")]
    class Form1 : UserFormBase
    {
        public Form1()
        {
        }

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_2").Specific));
            this.OnCustomInitialize();

        }

        /// <summary>
        /// Initialize form event. Called by framework before form creation.
        /// </summary>

        private void OnCustomInitialize()
        {

        }

        public void OnInitializeFormEvents()
        {

        }

        private SAPbouiCOM.StaticText StaticText0;
    }
}