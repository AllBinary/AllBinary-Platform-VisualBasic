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

    Public Class CustomTagSupport
        Inherits TagSupport
        Public f_commonStrings As CommonStrings
        Public f_tagStrings As TagStrings

        Public Sub New()
            Me.jfields_CustomTagSupport()
        End Sub

        Private Sub jfields_CustomTagSupport()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_tagStrings = TagStrings.getInstance()
        End Sub
    End Class

End Namespace

