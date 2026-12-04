' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' To change this license header, choose License Headers in Project Properties. 
' To change this template file, choose Tools | Templates 
' and open the template in the editor.  
Namespace AllBinary

    Public Class JTreeInterfaceFactory
        Public f_jTreeInterface As JTreeInterface
        Public Shared f_instance As JTreeInterfaceFactory

        Shared Sub New()
            JTreeInterfaceFactory.f_instance = New JTreeInterfaceFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As JTreeInterfaceFactory
        Return JTreeInterfaceFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub [set](ByVal jTreeInterface_ As JTreeInterface)
        Me.f_jTreeInterface = jTreeInterface_
        End Sub
    

        Public Overridable Overloads Function getJTreeInterface() As JTreeInterface
        Return Me.f_jTreeInterface
        End Function
    End Class

End Namespace

