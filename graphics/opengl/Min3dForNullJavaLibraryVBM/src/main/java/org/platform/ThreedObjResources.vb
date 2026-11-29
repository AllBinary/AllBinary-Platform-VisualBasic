' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class ThreedObjResources
        Public f_hashtable As ABHashtable
        Public Shared f_instance As ThreedObjResources

        Shared Sub New()
            ThreedObjResources.f_instance = New ThreedObjResources()
        End Sub

        Public Sub New()
            Me.jfields_ThreedObjResources()
        End Sub

        Private Sub jfields_ThreedObjResources()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreedObjResources
        Return ThreedObjResources.f_instance
        End Function
    

        Public Overridable Overloads Function [get](ByVal resourceName As String) As String
        Dim resourceName2 As String = CType(Me.f_hashtable.[get](resourceName), String)
        If resourceName2 IsNot Nothing Then
            Return resourceName2
        End If
        Return resourceName
        End Function
    End Class

End Namespace

