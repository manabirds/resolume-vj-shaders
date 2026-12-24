/*{ "ISFVSN": "2.0", "DESCRIPTION": "Deep-space nebula clouds, ionized gas filaments, and stardust for main visual loop.", "CREDIT": "Expert VJ", "CATEGORIES": ["NEBULA"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
    float f = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++) {
        f += amp * noise(p);
        p *= 2.0;
        amp *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * uScale;
    float n = fbm(p + vec2(t * 0.1, t * 0.05));
    float ridged = pow(1.0 - abs(fbm(p * 2.0 - t * 0.1) * 2.0 - 1.0), 3.0);
    
    float audioMod = shapeAudio(uAudioLow);
    vec3 col = mix(vec3(0.05, 0.02, 0.15), vec3(0.0, 0.5, 0.8), n * uDensity);
    col += vec3(0.8, 0.2, 0.6) * ridged * 0.7;
    col += vec3(1.0) * pow(noise(uv * 100.0), 10.0) * uStarfield;
    
    col *= (1.0 + audioMod);
    gl_FragColor = vec4(col, 1.0);
}
