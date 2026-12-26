import { FiAlertTriangle, FiSettings } from 'react-icons/fi';

export const navItems = [
    {
        section: 'Workspace',
        links: [
            {
                to: '/incidents', label: 'Incidents', icon: FiAlertTriangle
            }

        ]
    },
    {
        section: 'Admin',
        links: [
            {
                to: '/settings', label: 'Settings', icon: FiSettings
            }
        ]
    }
];
