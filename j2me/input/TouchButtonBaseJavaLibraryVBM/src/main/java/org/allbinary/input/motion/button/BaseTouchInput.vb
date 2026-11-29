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

    Public Class BaseTouchInput
        Public f_commonStrings As CommonStrings
        Public f_basicArrayListUtil As BasicArrayListUtil

        Private Sub jfields_BaseTouchInput()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BaseTouchInput()
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_basicArrayListUtil.getImmutableInstance()
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.getClass(Me)
        End Function
    End Class

End Namespace

