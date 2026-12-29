/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An optical diffraction grating interference pattern simulates 3-wavelength RGB chromatic dispersion across a pure pitch-black background.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 40.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 60.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float kick = shapeAudio(max(uAudioLow, audioBass));
    float shimmer = shapeAudio(max(uAudioHigh, audioHigh));
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    // Sharp crosshair laser central core
    vec2 dCenter = abs(uv);
    float crosshair = exp(-dCenter.x * uBeamSharpness * 3.0) + exp(-dCenter.y * uBeamSharpness * 3.0);
    crosshair *= smoothstep(0.0, 0.02, r);

    // Slit interference equation across 3 distinct wavelengths (R, G, B)
    vec3 lambda = vec3(0.68, 0.53, 0.44);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 3; i++) {
        float wl = (i == 0) ? lambda.r : ((i == 1) ? lambda.g : lambda.b);
        float phi = (r * uSlits / wl) - t * 4.0;
        float angularMod = cos(theta * 4.0 + float(i) * uDispersion * 3.14159);
        float grating = cos(phi + angularMod * 2.0);
        float beam = pow(max(0.0, grating), uBeamSharpness);
        
        // Radial fringe envelope with frequency jitter
        float env = exp(-r * (2.8 - kick * 0.8)) / (r + 0.08);
        float pulse = 1.0 + kick * 1.5 + shimmer * sin(t * 8.0 + r * 30.0);
        
        if (i == 0) col.r += beam * env * pulse * 1.3;
        else if (i == 1) col.g += beam * env * pulse * 1.0;
        else col.b += beam * env * pulse * 1.4;
    }

    col += vec3(crosshair * (1.2 + kick * 2.0));
    col *= uGlow;

    // Center safe zone mask
    col *= smoothstep(uCenterDim * 0.25, uCenterDim * 0.25 + 0.08, r);

    // Tonemap & Black floor cut
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
