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

    Public Class AndroidImageUtil
        Public Shared f_instance As AndroidImageUtil

        Shared Sub New()
            AndroidImageUtil.f_instance = New AndroidImageUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidImageUtil
        Return AndroidImageUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub paintBitmap(ByVal bitmap As Bitmap, ByVal originalBitmap As Bitmap, ByVal paint As Paint)
        bitmap.eraseColor(Color.f_TRANSPARENT)
        Dim canvas_ As Canvas = New Canvas()
        canvas_.setBitmap(bitmap)
        canvas_.drawBitmap(originalBitmap, 0.0F, 0.0F, paint)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal image_ As Image, ByVal originalImage As Image, ByVal paint_ As Paint)
        Dim androidImage As AndroidImageInterface = CType(image_, AndroidImageInterface)
        androidImage.getBitmap().eraseColor(Color.f_TRANSPARENT)
        Dim canvas_ As Canvas = androidImage.getCanvas()
        Dim originalAndroidImage As AndroidImageInterface = CType(originalImage, AndroidImageInterface)
        canvas_.drawBitmap(originalAndroidImage.getBitmap(), 0.0F, 0.0F, paint_)
        End Sub
    

        Public Overridable Overloads Sub rotate(ByVal image_ As Image, ByVal originalImage As Image, ByVal matrix_ As Matrix, ByVal paint As Paint)
        Dim androidImage As AndroidImageInterface = CType(image_, AndroidImageInterface)
        androidImage.getBitmap().eraseColor(Color.f_TRANSPARENT)
        Dim canvas_ As Canvas = androidImage.getCanvas()
        canvas_.concat(matrix_)
        Dim originalAndroidImage As AndroidImageInterface = CType(originalImage, AndroidImageInterface)
        canvas_.drawBitmap(originalAndroidImage.getBitmap(), 0.0F, 0.0F, paint)
        End Sub
    End Class

End Namespace

