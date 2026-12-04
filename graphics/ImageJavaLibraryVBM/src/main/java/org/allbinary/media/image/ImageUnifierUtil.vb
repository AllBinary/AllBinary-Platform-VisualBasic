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

    Public Class ImageUnifierUtil
        Public f_logUtil As LogUtil
        Public f_imageUtil As ImageUtil
        Public Shared f_instance As ImageUnifierUtil

        Shared Sub New()
            ImageUnifierUtil.f_instance = New ImageUnifierUtil()
        End Sub

        Private Sub jfields_ImageUnifierUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_imageUtil = ImageUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageUnifierUtil
        Return ImageUnifierUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageUnifierUtil()
        End Sub
    

        Public Overridable Overloads Function getDefaultConfiguration() As GraphicsConfiguration
        Dim ge As GraphicsEnvironment = GraphicsEnvironment.getLocalGraphicsEnvironment()
        Dim gd As GraphicsDevice = ge.getDefaultScreenDevice()
        Return gd.getDefaultConfiguration()
        End Function
    

        Public Overridable Overloads Function getImage(ByVal bufferedImageArray As BufferedImage(), ByVal imageUnifierProperties_ As ImageUnifierProperties) As BufferedImage
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.create(imageUnifierProperties_.getWidth(), imageUnifierProperties_.getHeight())
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Me.f_logUtil.putF("Setting Image - " & JR.str(commonLabels_.f_WIDTH_LABEL) & JR.str(newBufferedImage.getWidth()) & JR.str(commonLabels_.f_HEIGHT_LABEL) & JR.str(newBufferedImage.getHeight()), Me, "getImage")
        Dim g As Graphics2D = newBufferedImage.createGraphics()
        Dim columnIndex As Integer = 0
        Dim rowIndex As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImageArray.Length
            Dim x As Integer = imageUnifierProperties_.getImageUnifierCell().getWidth().intValue() * (JR.postInc(columnIndex))
            Dim y As Integer = imageUnifierProperties_.getImageUnifierCell().getHeight().intValue() * rowIndex
            Me.f_logUtil.putF("Adding Image: " & JR.str(index) & " x: " & JR.str(x) & " y: " & JR.str(y), Me, "getImage")
            g.drawImage(bufferedImageArray(index), x, y, imageUnifierProperties_.getImageUnifierCell().getWidth().intValue(), imageUnifierProperties_.getImageUnifierCell().getHeight().intValue(), Nothing)
            Dim totalColumnsMinusOne As Integer = (imageUnifierProperties_.getColumns().intValue() - 1)
            If columnIndex > totalColumnsMinusOne Then
                rowIndex += 1
                columnIndex = 0
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        g.dispose()
        Return newBufferedImage
        End Function
    End Class

End Namespace

