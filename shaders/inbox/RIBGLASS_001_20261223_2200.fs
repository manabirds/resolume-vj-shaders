/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Fluted Ribbed Glass Iridescence Visual [Layer 4]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
const float PI = 3.14159265359;

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    
    // Cylindrical lens rib normal calculation
    float ribCoord = fract(uv.x * uRibs) - 0.5;
    float ribNormX = ribCoord * 2.0;
    float ribLens = sqrt(max(0.0, 1.0 - ribNormX * ribNormX));
    
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float refrAmount = (uRefraction + audio * 0.1) * ribNormX * (1.0 - ribLens * 0.5);
    vec2 refrUV = uv + vec2(refrAmount, refrAmount * 0.3);
    
    // Flowing liquid fields
    float flowA = sin(refrUV.y * 3.5 + loopCirc.x * 2.0 + refrUV.x * 2.0);
    float flowB = cos(refrUV.x * 4.0 - loopCirc.y * 2.0 + flowA * 1.5);
    float fluid = flowA * 0.5 + flowB * 0.5 + sin(length(refrUV) * 4.0 - t);
    
    // Iridescent spectrum
    vec3 cA = vec3(0.5, 0.5, 0.5);
    vec3 cB = vec3(0.5, 0.5, 0.5) * uIridescence;
    vec3 cC = vec3(1.0, 1.0, 1.0);
    vec3 cD = vec3(0.0, 0.33, 0.67) + hueShift;
    
    // Chromatic dispersion through lens rib
    float disp = 0.04 * (1.0 + audio * 0.8);
    float redSample = fluid + refrNormX * disp;
    float greenSample = fluid;
    float blueSample = fluid - refrNormX * disp;
    
    vec3 col;
    col.r = cosinePalette(redSample, cA, cB, cC, cD).r;
    col.g = cosinePalette(greenSample, cA, cB, cC, cD).g;
    col.b = cosinePalette(blueSample, cA, cB, cC, cD).b;
    
    // Glass specular reflection highlight
    float spec = pow(max(0.0, 1.0 - abs(ribNormX)), 16.0) * 1.4;
    float ribShadow = smoothstep(0.48, 0.40, abs(ribCoord));
    
    col = mix(col * primaryColor.rgb, vec3(1.0), spec * 0.8);
    col *= ribShadow;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
