/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Three frequency-separated banks of razor-thin acoustic harp strings oscillate across upper and lower horizontal registers, snapping into crisp standing-wave nodes against wide pitch-black negative space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    float aMid = shapeAudio(uAudioMid);
    float aHigh = shapeAudio(uAudioHigh);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yBase = -0.6 + fi * (1.2 / 15.0);
        
        float freqWeight = (fi < 5.0) ? aLow : ((fi < 11.0) ? aMid : aHigh);
        float mode = uHarmonics + mod(fi, 3.0);
        float omega = t * (1.0 + fi * 0.15);
        
        float xNorm = uv.x;
        float disp = sin(PI * mode * (xNorm + 0.5)) * sin(omega) * uAmplitude * (1.0 + 3.0 * freqWeight);
        float dist = abs(uv.y - (yBase + disp));
        
        float filament = smoothstep(0.008, 0.0, dist);
        vec3 stringCol = mix(vec3(0.1, 0.9, 1.0), vec3(0.7, 0.2, 1.0), fi / 16.0);
        stringCol = mix(stringCol, vec3(1.0), step(14.0, fi));
        col += filament * stringCol * (1.0 + 2.0 * freqWeight);
    }
    
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
