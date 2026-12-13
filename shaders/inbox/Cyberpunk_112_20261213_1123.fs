/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "neonColorA", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "neonColorB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(p.x * 0.8660254 + p.y * 0.5, p.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    
    float loopT = fract(TIME * speed * 0.125 + phase * 0.25);
    float bassPulse = 1.0 + 0.35 * audioBass;
    
    vec3 finalCol = vec3(0.0);
    
    for (float i = 0.0; i < 12.0; i++) {
        if (i >= gateCount) break;
        float zNorm = fract(i / gateCount + loopT);
        float z = 1.0 - zNorm;
        float scale = 0.05 + 1.8 * pow(z, 2.2) * bassPulse;
        vec2 p = uv / scale;
        
        float rotA = sin((1.0 - z) * 3.1415926) * 0.5;
        float cr = cos(rotA); float sr = sin(rotA);
        p = mat2(cr, -sr, sr, cr) * p;
        
        float d = abs(hexDist(p) - 1.0) * scale;
        float intensity = glowWidth / (d + glowWidth * 0.6);
        intensity *= smoothstep(0.02, 0.15, zNorm) * (1.0 - zNorm);
        
        vec3 col = mix(neonColorA.rgb, neonColorB.rgb, fract(i * 0.35 + loopT));
        finalCol += col * intensity;
    }
    
    if (laserBeams > 0.01) {
        float fan = pow(abs(sin(angle * 3.0 + sin(TIME * speed * 0.5) * 1.5)), 32.0);
        fan *= smoothstep(0.0, 0.6, r);
        finalCol += neonColorA.rgb * fan * (0.8 + 0.5 * audioHigh) * laserBeams;
    }
    
    finalCol = pow(finalCol, vec3(0.9));
    if (abs(hueShift) > 0.001) {
        vec3 hsv = vec3(fract(hueShift), 0.9, 1.0);
        finalCol = mix(finalCol, finalCol * hsv2rgb(hsv), 0.5);
    }
    
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}
