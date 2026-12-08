/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Tunnel and Laser Fans",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(in vec2 p, in float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Beat reactive motion
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float t = TIME * speed * 1.5 + phase * 0.2;
    
    // 3D perspective projection setup
    vec3 p = vec3(uv, 0.4);
    float pLen = length(p.xy);
    if (pLen < 0.001) pLen = 0.001;
    
    // Calculate tunnel depth Z
    float z = 1.0 / pLen;
    vec2 st = p.xy * z;
    
    // Apply twist and symmetry
    st *= rot(z * twistAmount * 0.1 + t * 0.2);
    st = abs(st);
    
    // Audio responsiveness boost
    float audioBoost = 1.0 + audioBass * 0.8 + beat * 0.4;
    
    // Repeated Tunnel Rings (Hexagons)
    float modZ = fract((z * 0.2 * tunnelDensity) - t);
    float ringIdx = floor((z * 0.2 * tunnelDensity) - t);
    
    float hexDist = abs(sdHexagon(st, 1.5)) - 0.03;
    float ringGlow = 0.015 / (abs(hexDist) + 0.01);
    ringGlow *= smoothstep(1.0, 0.0, modZ) * smoothstep(0.0, 0.1, modZ); // Depth fade
    
    // Laser Fans
    vec2 laserUV = uv * rot(sin(t * 0.5) * 0.2);
    float angle = atan(abs(laserUV.x), -laserUV.y);
    float fan = sin(angle * 12.0 + t * 4.0);
    float laserGlow = 0.003 / (abs(fan) + 0.005);
    laserGlow *= smoothstep(0.8, 0.1, length(uv));
    
    // Combine colors
    vec3 colPrimary = primaryColor.rgb;
    vec3 colSecondary = secondaryColor.rgb;
    
    // Hue shift overlay
    if (hueShift > 0.001) {
        colPrimary = hsv2rgb(vec3(hueShift, 0.8, 1.0));
        colSecondary = hsv2rgb(vec3(fract(hueShift + 0.5), 0.9, 1.0));
    }
    
    vec3 finalCol = vec3(0.0);
    
    // Tunnel lights
    finalCol += mix(colPrimary, colSecondary, sin(ringIdx * 0.5 + t) * 0.5 + 0.5) * ringGlow * audioBoost;
    
    // Laser fan overlay
    finalCol += colSecondary * laserGlow * (1.0 + audioMed * 1.2) * 1.5;
    
    // Master intensity scaling
    finalCol *= glowIntensity;
    
    // Soft compression to avoid standard whiteout
    finalCol = finalCol / (1.0 + finalCol * 0.5);
    
    // Layer 3 Additive Alpha calculation (Max channel blending)
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalCol, alpha);
}
