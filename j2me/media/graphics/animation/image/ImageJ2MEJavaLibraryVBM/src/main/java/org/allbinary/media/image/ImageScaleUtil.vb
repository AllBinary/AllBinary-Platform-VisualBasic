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

    Public Class ImageScaleUtil
        Public Shared f_instance As ImageScaleUtil

        Shared Sub New()
            ImageScaleUtil.f_instance = New ImageScaleUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageScaleUtil
        Return ImageScaleUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function createImage2(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleNominatorX As Single, ByVal scaleDenominatorX As Single, ByVal scaleNominatorY As Single, ByVal scaleDenominatorY As Single, ByVal cached As Boolean) As Image
        Return Me.createImage3(imageCache_, originalImage, scaleNominatorX, scaleDenominatorX, scaleNominatorY, scaleDenominatorY, cached, True)
        End Function
    

        Public Overridable Overloads Function createImage3(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleNominatorX As Single, ByVal scaleDenominatorX As Single, ByVal scaleNominatorY As Single, ByVal scaleDenominatorY As Single, ByVal cached As Boolean, ByVal mutable As Boolean) As Image
        Return originalImage
        End Function
    End Class

End Namespace

