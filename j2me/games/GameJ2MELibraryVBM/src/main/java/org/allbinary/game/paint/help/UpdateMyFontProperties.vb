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

    Public Class UpdateMyFontProperties
        Public f_actionStringArray As String()
        Public f_keymappingBeginWidthArray As Integer()
        Public f_actionStringDeltaXArray As Integer()
        Public f_inputDeltaXArray As Integer()()
        Public f_sepArray As String()()
        Public f_sepWidthArray As Integer()()
        Public f_charHeight As Integer

        Public Sub New()
            Me.jfields_UpdateMyFontProperties()
        End Sub

        Private Sub jfields_UpdateMyFontProperties()
            Me.f_actionStringArray = StringUtil.getInstance().getArrayInstance()
            Me.f_keymappingBeginWidthArray = NullUtil.getInstance().f_NULL_INT_ARRAY
            Me.f_actionStringDeltaXArray = NullUtil.getInstance().f_NULL_INT_ARRAY
            Me.f_inputDeltaXArray = NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY
            Me.f_sepArray = StringUtil.getInstance().f_ONE_EMPTY_STRING_ARRAY_OF_ARRAYS
            Me.f_sepWidthArray = NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY
        End Sub
    End Class

End Namespace

