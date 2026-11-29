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

    Public Class ImageRotationUtil
        Public f_imageSwtRotationUtil As ImageSwtRotationUtil
        Public f_features As Features
        Public Shared f_instance As ImageRotationUtil

        Shared Sub New()
            ImageRotationUtil.f_instance = New ImageRotationUtil()
        End Sub

        Private Sub jfields_ImageRotationUtil()
            Me.f_imageSwtRotationUtil = ImageSwtRotationUtil.getInstance()
            Me.f_features = Features.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageRotationUtil
        Return ImageRotationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageRotationUtil()
        End Sub
    

        Public Overridable Overloads Sub rotateImage(ByVal originalImage As Image, ByVal image As Image, ByVal totalAngle As Integer)
        Dim originalImage2 As Image = originalImage
        If Me.f_features.isFeature(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            If image.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image)
                openGLESImage.f_openGLESImageProperties.f_angle = totalAngle
                Return
            Else
                PreLogUtil.put("OpenGL but image is: " & JR.str(image) & " type: " & JR.str(image.[getType]()), Me, "rotateImage")
            End If
        End If
        Dim originalSwtImage As Image = (CType(originalImage2.getImage(), Image))
        Dim gc As GC = Nothing
        Dim copySwtImage As Image = Nothing
        If image.isMutable() Then
            Dim swtImage As SwtMutableImage = CType(image, SwtMutableImage)
            copySwtImage = CType(swtImage.getImage(), Image)
            gc = swtImage.getGc()
            Me.f_imageSwtRotationUtil.rotateImage(originalSwtImage, copySwtImage, gc, totalAngle)
        Else
            PreLogUtil.put("No rotation for: " & JR.str(JR.toString(image)), Me, "rotateImage")
        End If
        End Sub
    

        Public Overridable Overloads Function createRotatedImage(ByVal originalImage As Image, ByVal rotationInDegrees As Integer) As Image
        Return originalImage
        End Function
    End Class

End Namespace

