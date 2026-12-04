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

    Public Class AcceptableResponse
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_AcceptableResponse()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal candidate As String, ByVal tagName As String, ByVal index As Integer)
            Me.jfields_AcceptableResponse()
        Me.f_logUtil.putF(tagName, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim acceptableResponseUtil_ As AcceptableResponseUtil = AcceptableResponseUtil.getInstance()
        acceptableResponseUtil_.f_candidateVector.addAt(index, candidate)
        acceptableResponseUtil_.f_tagNameVector.addAt(index, tagName)
        End Sub
    End Class

End Namespace

