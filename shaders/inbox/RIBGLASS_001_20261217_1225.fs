/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioMod = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 0.35;
    
    // Periodic Fluted Rib Lens Simulation
    float ribCoord = uv.x * uRibs;
    float ribFract = fract(ribCoord) - 0.5;
    float ribIdx = floor(ribCoord);
    float lensNormal = ribFract * 2.0;
    float refrStrength = (uRefraction + audioMod * 0.15) * (1.0 - ribFract * ribFract * 4.0);
    
    vec2 refrUV = uv + vec2(lensNormal * refrStrength, sin(lensNormal * 3.14159) * 0.02);
    
    // Flowing liquid plasma background
    float wave1 = sin(refrUV.y * 3.5 + cos(t) * 1.5 + ribIdx * 0.08);
    float wave2 = cos(refrUV.x * 2.5 + sin(t) * 1.8 + refrUV.y * 1.2);
    float flow = wave1 * 0.5 + wave2 * 0.5 + t * 0.25;
    
    // Iridescent Cosine Palettes with Chromatic Aberration
    vec3 cA = vec3(0.5, 0.5, 0.5);
    vec3 cB = vec3(0.5, 0.5, 0.5);
    vec3 cC = vec3(1.0, 1.0, 1.0) * uIridescence;
    vec3 cD = vec3(0.0, 0.33, 0.67) + hueShift;
    
    float disp = 0.04 * lensNormal;
    vec3 col;
    col.r = cosinePalette(flow - disp, cA, cB, cC, cD).r;
    col.g = cosinePalette(flow, cA, cB, cC, cD).g;
    col.b = cosinePalette(flow + disp, cA, cB, cC, cD).b;
    
    // Rib edge highlights & internal reflections
    float edge = exp(-abs(ribFract) * 14.0);
    float spec = pow(max(1.0 - abs(lensNormal), 0.0), 8.0) * 0.6;
    col += vec3(edge * 0.45 + spec);
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}
