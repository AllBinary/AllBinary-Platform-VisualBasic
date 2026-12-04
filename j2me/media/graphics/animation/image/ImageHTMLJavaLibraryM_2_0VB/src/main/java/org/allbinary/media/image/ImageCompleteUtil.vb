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

    Public Class ImageCompleteUtil
        Public f_ISREADY As String
        Public f_COMPLETE As String
        Public Shared f_instance As ImageCompleteUtil

        Shared Sub New()
            ImageCompleteUtil.f_instance = New ImageCompleteUtil()
        End Sub

        Public Sub New()
            Me.jfields_ImageCompleteUtil()
        End Sub

        Private Sub jfields_ImageCompleteUtil()
            Me.f_ISREADY = "isReady"
            Me.f_COMPLETE = "Image loading complete for: "
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageCompleteUtil
        Return ImageCompleteUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub waitForImage(ByVal image_ As Image, ByVal name As String)
        End Sub
    

        Public Overridable Overloads Function isReady(ByVal image_ As Image, ByVal name As String, ByVal timeDelayHelper_ As TimeDelayHelper) As Boolean
        Dim playnImage_ As PlaynImage = CType(image_, PlaynImage)
        Dim playnCoreImage As CoreImage = CType(playnImage_.getImage(), CoreImage)
        If (Not (playnCoreImage.isReady())) OrElse ((playnCoreImage.width() + playnCoreImage.height()) <= 0) Then
            Me.handleTimeout(name)
            Return False
        End If
        If Not (image_.isReady()) Then
            image_.init(image_.getImage())
            If Not (image_.isReady()) Then
                PreLogUtil.put("Waiting for Not Ready Image: " & JR.str(image_.getName()), Me, Me.f_ISREADY)
            End If
        End If
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        PreLogUtil.put(JR.str(Me.f_COMPLETE) & JR.str(image_.getName()), Me, commonStrings_.f_SUCCESS)
        Return True
        End Function
    

        Public Overridable Overloads Sub handleTimeout(ByVal name As String)
        End Sub
    

        Public Overridable Overloads Sub waitForAll()
        End Sub
    End Class

End Namespace

