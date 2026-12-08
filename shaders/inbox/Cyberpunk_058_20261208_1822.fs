/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-impact mainstage 3D neon hexagon tunnel overlay.",
  "CREDITS": "VJ Shader Programmer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Audio dynamic pulses
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioBoost = 1.0 + audioBass * 0.8 + beatPulse * 0.4;
    
    // Camera setup with axial safety space
    float zSpeed = TIME * speed * 2.0;
    float dist = length(uv);
    
    // Tunnel polar mapping with smooth rotation twist
    float angle = atan(uv.y, uv.x);
    angle += sin(uv.y * 2.0 + TIME) * twist * 0.5;
    
    // Perspective warp
    float z = 1.0 / max(dist, 0.05);
    vec2 gridUV = vec2(angle / (PI / 3.0), z * 0.5 * gateDensity + zSpeed);
    
    // 3D Geometry evaluation via Hexagonal repetition
    vec2 pHex = vec2(cos(angle), sin(angle)) * (1.0 / z) * tunnelScale * 4.0;
    float dHex = abs(sdHexagon(pHex, 0.35)) - 0.02;
    
    // Slice longitudinal lines & z-indexed tunnel gates
    float gateZ = abs(fract(gridUV.y) - 0.5) * 2.0;
    float lineZ = abs(fract(gridUV.x * 3.0) - 0.5) * 2.0;
    
    // Combine edges into volumetric neon beams
    float edge = min(dHex * 12.0, gateZ * 4.0);
    edge = max(edge, 0.001);
    
    // Neon Glow Math
    float glow = 0.015 / (edge + 0.005);
    glow *= smoothstep(2.5, 0.2, dist); // Distance attenuation
    
    // Dynamic Dual Color Scheme
    float colorMix = sin(z * 0.2 - TIME * 1.5 + hueShift * 6.28) * 0.5 + 0.5;
    vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
    
    // Shift HSV for vivid chromatic dynamic range
    baseCol = hsv2rgb(vec3(fract(hueShift + colorMix * 0.3), 0.85, 1.0));
    
    // Final color accumulation
    vec3 finalColor = baseCol * glow * glowIntensity * audioBoost;
    
    // Center flare spotlight highlight
    float centerSpot = smoothstep(0.3, 0.0, dist);
    finalColor += baseCol * centerSpot * (0.2 + beatPulse * 0.5);
    
    // Tone mapping to prevent hard whiteout clipping
    finalColor = finalColor / (1.0 + finalColor * 0.5);
    
    // Crisp Layer 3 Alpha blending key (max channel thresholding)
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, alpha);
}