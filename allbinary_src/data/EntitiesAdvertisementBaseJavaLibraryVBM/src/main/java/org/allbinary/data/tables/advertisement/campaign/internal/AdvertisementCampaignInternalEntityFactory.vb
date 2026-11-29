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

    Public Class AdvertisementCampaignInternalEntityFactory
        Public Const f_CLASSNAME As String = "org.allbinary.data.tables.AdvertisementCampaignEntity"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AdvertisementCampaignInternalEntityInterface
        Dim logUtil As LogUtil = LogUtil.getInstance()
        Try
            Return CType(New AdvertisementCampaignInternalEntity(), AdvertisementCampaignInternalEntityInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                logUtil.put(commonStrings.f_EXCEPTION, "AdvertisementCampaignEntityFactory", commonStrings.f_GET_INSTANCE, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

