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

    Public Class MagicGameObject
        Inherits MeteredGameObject
        Implements MagicGameObjectInterface
        Public f_MP_LABEL As String

        Private Sub jfields_MagicGameObject()
            Me.f_MP_LABEL = "MP:"
        End Sub
    

        Public Sub New(ByVal bufferedImage As BufferedImage(), ByVal minX As Object, ByVal maxX As Object, ByVal y As Object)
            MyBase.New(bufferedImage, minX, maxX, y)
            Me.jfields_MagicGameObject()
        
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append(Me.f_MP_LABEL)
        stringBuffer.append(MyBase.ToString())
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_MeteredGameObjectInterface_getRatios_1() As Object() Implements MeteredGameObjectInterface.getRatios
            Return Me.getRatios()
        End Function

        Private Function jimpl_MeteredGameObjectInterface_isGood_2() As Boolean Implements MeteredGameObjectInterface.isGood
            Return Me.isGood()
        End Function

        Private Function jimpl_MeteredGameObjectInterface_isDropping_3() As Boolean Implements MeteredGameObjectInterface.isDropping
            Return Me.isDropping()
        End Function
    End Class

End Namespace

