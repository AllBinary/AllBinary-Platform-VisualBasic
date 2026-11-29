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

    Public Class GameFeatureEvent
        Inherits AllBinaryEventObject
        Public f_whatChanged As String
    

        Public Sub New(ByVal anyType As Object, ByVal whatChanged As String)
            MyBase.New(anyType)
        
        Me.f_whatChanged = whatChanged
        End Sub
    

        Public Overridable Overloads Function getWhatChanged() As String
        Return Me.f_whatChanged
        End Function
    

        Public Overridable Overloads Function getGameOption() As Object
        Return Me.getSource()
        End Function
    End Class

End Namespace

