/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole streamlines arc gracefully between twin focal poles suspended in pitch-black space, carrying tightly spaced luminous flux packets along closed outer loops that bow and compress gently as pole separation breathes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lp = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = lp * 6.2831853;
    float kick = shapeAudio(audioLow);
    
    uv *= uScale;
    vec2 p1 = vec2(-uPoleDist, 0.0);
    vec2 p2 = vec2(uPoleDist, 0.0);
    
    float d1 = length(uv - p1);
    float d2 = length(uv - p2);
    float stream = log(max(d1, 0.01)) - log(max(d2, 0.01)) + sin(t * uPulseRate);
    
    float lines = abs(fract(stream * uFieldDensity / 6.2831853) - 0.5);
    float fw = fwidth(stream * uFieldDensity);
    float field = smoothstep(fw * 2.0, 0.0, lines);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * field * uGlow * (1.0 + kick);
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
