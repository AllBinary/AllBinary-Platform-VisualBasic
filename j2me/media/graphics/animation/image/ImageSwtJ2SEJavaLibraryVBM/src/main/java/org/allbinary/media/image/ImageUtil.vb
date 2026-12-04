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

    Public Class ImageUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_IIOIMAGE_POOL_NAME As String
        Public f_CREATE_BUFFERED_IMAGE As String
        Public Shared f_instance As ImageUtil

        Shared Sub New()
            ImageUtil.f_instance = New ImageUtil()
        End Sub

        Private Sub jfields_ImageUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_IIOIMAGE_POOL_NAME = "IIOIMAGE_POOL_NAME"
            Me.f_CREATE_BUFFERED_IMAGE = "createBufferedImage"
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageUtil
        Return ImageUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageUtil()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function create(ByVal width As Integer, ByVal height As Integer) As Image
        Dim display As EclipseDisplay = BareMain.f_shell.getDisplay()
        Return New Image(display, width, height)
        End Function
    

        Public Overridable Overloads Function createBufferedImage(ByVal bufferedImageArray As Image(), ByVal percent As Integer, ByVal scale As Boolean) As Image()
        Dim size As Integer = bufferedImageArray.Length
        Dim scaledBufferedImageArray As Image() = New Image((size) - 1) {}
        Dim bufferedImage As Image = Nothing
        Dim imageData_ As ImageData = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            bufferedImage = bufferedImageArray(index)
            imageData_ = bufferedImage.getImageData()
            Dim newWidth As Integer = ((imageData_.f_width * percent) \ 100)
            Dim newHeight As Integer = ((imageData_.f_height * percent) \ 100)
            scaledBufferedImageArray(index) = Me.createBufferedImage5(bufferedImage, newWidth, newHeight, scale)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return scaledBufferedImageArray
        End Function
    

        Public Overridable Overloads Function createBufferedImage2(ByVal bufferedImageArray As Image(), ByVal percent As Single, ByVal scale As Boolean) As Image()
        Dim size As Integer = bufferedImageArray.Length
        Dim scaledBufferedImageArray As Image() = New Image((size) - 1) {}
        Dim bufferedImage As Image = Nothing
        Dim imageData_ As ImageData = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            bufferedImage = bufferedImageArray(index)
            imageData_ = bufferedImage.getImageData()
            Dim newWidth As Integer = JR.d2i((imageData_.f_width * percent))
            Dim newHeight As Integer = JR.d2i((imageData_.f_height * percent))
            scaledBufferedImageArray(index) = Me.createBufferedImage5(bufferedImage, newWidth, newHeight, scale)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return scaledBufferedImageArray
        End Function
    

        Public Overridable Overloads Function createBufferedImage3(ByVal bufferedImageArray As Image(), ByVal width As Integer, ByVal height As Integer, ByVal scale As Boolean) As Image()
        Dim size As Integer = bufferedImageArray.Length
        Dim scaledBufferedImageArray As Image() = New Image((size) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < size
            scaledBufferedImageArray(index) = Me.createBufferedImage5(bufferedImageArray(index), width, height, scale)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return scaledBufferedImageArray
        End Function
    

        Public Overridable Overloads Function createBufferedImage4(ByVal bufferedImage As Image, ByVal newWidth As Integer, ByVal newHeight As Integer) As Image
        Return Me.createBufferedImage5(bufferedImage, newWidth, newHeight, True)
        End Function
    

        Public Overridable Overloads Function createBufferedImage5(ByVal bufferedImage As Image, ByVal newWidth As Integer, ByVal newHeight As Integer, ByVal scale As Boolean) As Image
        Return Me.createBufferedImage6(bufferedImage, newWidth, newHeight, scale, False)
        End Function
    

        Public Overridable Overloads Function createBufferedImage6(ByVal bufferedImage As Image, ByVal newWidth As Integer, ByVal newHeight As Integer, ByVal scale As Boolean, ByVal allowTranslate As Boolean) As Image
        Dim imageData_ As ImageData = bufferedImage.getImageData()
        Dim width As Single = imageData_.f_width
        Dim height As Single = imageData_.f_height
        Dim d_newWidth As Single = newWidth
        Dim d_newHeight As Single = newHeight
        Dim widthRatio As Single = d_newWidth / width
        Dim heightRatio As Single = d_newHeight / height
        Dim ratioX As Single = 1.0F
        Dim ratioY As Single = 1.0F
        If scale Then
            ratioX = widthRatio
            ratioY = heightRatio
        End If
        Me.f_logUtil.putF(JR.toString(New StringMaker().appendfloat(width).append(Me.f_commonSeps.f_FORWARD_SLASH).appendfloat(height).append(Me.f_commonSeps.f_COLON).appendint(newWidth).append(Me.f_commonSeps.f_FORWARD_SLASH).appendint(newHeight).append(Me.f_commonSeps.f_COLON).appendfloat(widthRatio).append(Me.f_commonSeps.f_FORWARD_SLASH).appendfloat(heightRatio)), Me, Me.f_CREATE_BUFFERED_IMAGE)
        Dim dx As Single = 0
        Dim dy As Single = 0
        If (Not (scale)) AndAlso allowTranslate Then
            dx = (newWidth - width) / 2
            dy = (newHeight - height) / 2
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Translate dx: ").appendfloat(dx).append(" dy: ").appendfloat(dy)), Me, Me.f_CREATE_BUFFERED_IMAGE)
        End If
        Dim newBufferedImage As Image = New Image(BareMain.f_shell.getDisplay(), newWidth, newHeight)
        Dim gc_ As GC = New GC(newBufferedImage)
        Dim affineTransform As Transform = New Transform(gc_.getDevice())
        affineTransform.scale(ratioX, ratioY)
        affineTransform.translate(dx, dy)
        gc_.setTransform(affineTransform)
        gc_.setAntialias(SWT.f_ON)
        gc_.setInterpolation(SWT.f_HIGH)
        gc_.drawImage(bufferedImage, 0, 0, bufferedImage.getBounds().f_width, bufferedImage.getBounds().f_height, 0, 0, newWidth, newHeight)
        gc_.dispose()
        Return newBufferedImage
        End Function
    

        Public Overridable Overloads Function drawTransformedImage(ByVal image_ As Image, ByVal parent As Composite, ByVal dx As Integer, ByVal dy As Integer, ByVal width As Integer, ByVal height As Integer) As Canvas
        Dim imageCanvas As Canvas = New Canvas(parent, SWT.f_NONE_u4)
        imageCanvas.addPaintListener(New ImageUtil_jAnon1(Me, dx, dy, image_, width, height))
        Return imageCanvas
        End Function
    

        Public Overridable Overloads Function toString(ByVal bufferedImage As Image) As String
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim imageData_ As ImageData = bufferedImage.getImageData()
        stringBuffer.append(" org.eclipse.swt.graphics.Image: ")
        stringBuffer.append(commonLabels_.f_WIDTH_LABEL)
        stringBuffer.appendint(imageData_.f_width)
        stringBuffer.append(commonLabels_.f_HEIGHT_LABEL)
        stringBuffer.appendint(imageData_.f_height)
        stringBuffer.append(" Type: ")
        stringBuffer.appendint(CInt(imageData_.f_type))
        Return JR.toString(stringBuffer)
        End Function
    End Class

    Public Class ImageUtil_jAnon1
        Implements PaintListener
        Public jouter As ImageUtil
        Public jc_dx As Integer
        Public jc_dy As Integer
        Public jc_image As Image
        Public jc_width As Integer
        Public jc_height As Integer

        Public Sub New(ByVal jouter As ImageUtil, ByVal jc_dx As Integer, ByVal jc_dy As Integer, ByVal jc_image As Image, ByVal jc_width As Integer, ByVal jc_height As Integer)
            Me.jouter = jouter
            Me.jc_dx = jc_dx
            Me.jc_dy = jc_dy
            Me.jc_image = jc_image
            Me.jc_width = jc_width
            Me.jc_height = jc_height
        End Sub

        Public Overloads Sub paintControl(ByVal event_ As PaintEvent)
                Dim gc_ As GC = event_.f_gc
                Dim affineTransform As Transform = New Transform(gc_.getDevice())
                affineTransform.translate(Me.jc_dx, Me.jc_dy)
                gc_.setAntialias(SWT.f_ON)
                gc_.setInterpolation(SWT.f_HIGH)
                gc_.drawImage(Me.jc_image, 0, 0, Me.jc_image.getBounds().f_width, Me.jc_image.getBounds().f_height, 0, 0, Me.jc_width, Me.jc_height)
        End Sub

        Private Sub jimpl_PaintListener_paintControl_1(ByVal jp0 As PaintEvent) Implements PaintListener.paintControl
            Me.paintControl(jp0)
        End Sub
    End Class

End Namespace

