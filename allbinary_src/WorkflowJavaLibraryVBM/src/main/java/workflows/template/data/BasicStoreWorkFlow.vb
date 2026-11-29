' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class BasicStoreWorkFlow
        Inherits BasicWorkFlow
        Implements StoreWorkFlowInterface
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext)
        
        End Sub
    

        Public Overridable Overloads Function getStoreName() As String
        Return CType(Me.getPropertiesHashMap().[get](StoreFrontData.getInstance().f_NAME), String)
        End Function

        Private Function jimpl_StoreWorkFlowInterface_getStoreName_1() As String Implements StoreWorkFlowInterface.getStoreName
            Return Me.getStoreName()
        End Function

        Private Function jimpl_WorkFlowInterface_getName_1() As String Implements WorkFlowInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_WorkFlowInterface_process_2() As Object Implements WorkFlowInterface.process
            Return Me.process()
        End Function
    End Class

End Namespace

