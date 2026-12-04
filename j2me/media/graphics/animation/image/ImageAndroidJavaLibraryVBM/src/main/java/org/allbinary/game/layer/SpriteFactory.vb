' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class SpriteFactory
        Implements SpriteFactoryInterface
        Public f_logUtil As LogUtil
        Public Shared f_instance As SpriteFactory

        Shared Sub New()
            SpriteFactory.f_instance = New SpriteFactory()
        End Sub

        Public Sub New()
            Me.jfields_SpriteFactory()
        End Sub

        Private Sub jfields_SpriteFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As SpriteFactory
        Return SpriteFactory.f_instance
        End Function
    

        Public Overridable Overloads Function createSprite(ByVal image_ As Image, ByVal frameWidth As Integer, ByVal frameHeight As Integer) As Sprite
        Return New Sprite(image_, frameWidth, frameHeight, image_.getWidth() \ frameWidth, image_.getHeight() \ frameHeight)
        End Function

        Private Function jimpl_SpriteFactoryInterface_createSprite_1(ByVal jp0 As Image, ByVal jp1 As Integer, ByVal jp2 As Integer) As Sprite Implements SpriteFactoryInterface.createSprite
            Return Me.createSprite(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

