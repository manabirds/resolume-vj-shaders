/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scanDensity", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    // Horizontal glitch displacement slice
    float slice = step(0.92, sin(uv.y * 30.0 + t * 5.0)) * (audioMed * 0.5 + 0.2) * glitchAmount;
    uv.x += slice * (fract(sin(t) * 43758.5453) - 0.5);
    
    // Cyber data streams
    float gridY = uv.y * scanDensity + t * 4.0;
    float dataLine = step(0.7, fract(sin(floor(gridY) + t) * 43758.5453));
    float streamPattern = smoothstep(0.4, 0.5, abs(fract(gridY) - 0.5)) * dataLine;
    
    // Glowing central perspective grid lines
    float persp = abs(uv.x) / (abs(uv.y) + 0.1);
    float vLines = smoothstep(0.05, 0.0, abs(fract(persp * 5.0 - t) - 0.5));
    
    float intensity = (streamPattern + vLines * 0.8) * (1.0 + audioBass * 1.5);
    
    vec3 baseCol = neonColor.rgb;
    vec3 altCol = hsv2rgb(vec3(fract(hueShift + uv.y * 0.2), 0.9, 1.0));
    
    vec3 col = mix(baseCol, altCol, abs(uv.x)) * intensity * glowIntensity;
    
    // Horizontal scanlines overlay
    float scanline = sin(gl_FragCoord.y * 1.5) * 0.15;
    col -= scanline;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
