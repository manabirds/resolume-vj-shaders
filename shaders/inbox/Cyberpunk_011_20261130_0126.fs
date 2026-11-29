/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "LABEL": "Cyber Holo Scanner",
  "INPUTS": [
    { "NAME": "speed", "LABEL": "Speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "LABEL": "Hue Shift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringRadius", "LABEL": "Radius", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "ringDensity", "LABEL": "Ring Density", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 15.0 },
    { "NAME": "gridIntensity", "LABEL": "Grid Intensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "scannerPulse", "LABEL": "Scanner Pulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowAmount", "LABEL": "Glow Amount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "strobeFreq", "LABEL": "Strobe (Flash)", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Holographic concentric rings
    float ringPattern = sin(r * ringDensity * 12.0 - t * 4.0);
    ringPattern = smoothstep(0.7, 0.98, ringPattern);
    
    // Rotating radar scanner ray
    float rayAngle = a - t * 2.0;
    float ray = pow(max(0.0, cos(rayAngle * 2.0)), 12.0) * scannerPulse;
    
    // Cyber tech grid background
    vec2 gridUV = fract(uv * 10.0) - 0.5;
    float gridLine = smoothstep(0.44, 0.48, max(abs(gridUV.x), abs(gridUV.y))) * gridIntensity;
    
    // Distance fade out
    float fade = smoothstep(ringRadius + 0.25, ringRadius, r) * smoothstep(0.02, 0.1, r);
    
    // Combine patterns
    float light = (ringPattern + ray + gridLine) * fade;
    
    // Dynamic Hue Color Calculation
    vec3 baseColor = hsv2rgb(vec3(hueShift + r * 0.4 + t * 0.05, 0.85, 1.0));
    vec3 finalColor = baseColor * light * glowAmount;
    
    // Safe Strobe logic (defaults to 0.0/off)
    if (strobeFreq > 0.01) {
        float strobe = step(0.5, fract(TIME * strobeFreq * 12.0));
        finalColor *= strobe;
    }
    
    // Calculate luminance for alpha transparency mapping
    float luma = dot(finalColor, vec3(0.299, 0.587, 0.114));
    float alpha = clamp(luma * 1.8, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, alpha);
}