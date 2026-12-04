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

    Public Class OSGIActivatorUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub registerAsService(ByVal bundleContext_ As BundleContext, ByVal anyType As Object, ByVal serviceName As String)
        OSGIActivatorUtil.registerAsService(bundleContext_, anyType, serviceName, StdUtil.getInstance().createHashtable())
        End Sub
    

        Public Shared Overloads Sub registerAsService(ByVal bundleContext_ As BundleContext, ByVal anyType As Object, ByVal serviceName As String, ByVal properties As ABHashtable)
        Dim serviceRegistration_ As ServiceRegistration = bundleContext_.registerService(serviceName, anyType, properties)
        Dim serviceReference_ As ServiceReference = serviceRegistration_.getReference()
        serviceReference_ = bundleContext_.getServiceReference(serviceName)
        If JR.same(serviceReference_, NullServiceReferenceFactory.getInstance().f_NULL_SERVICE_REFERENCE) Then
            Throw JR.toThrow(New JException("No Such Service Reference"))
        End If
        End Sub
    End Class

End Namespace

