/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines radiating from twin poles.", "CREDIT": "Expert VJ", "CATEGORIES": ["MAGFIELD"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    uv *= uScale;
    vec2 p1 = vec2(-uPoleDist, 0.0);
    vec2 p2 = vec2(uPoleDist, 0.0);
    
    float d1 = length(uv - p1);
    float d2 = length(uv - p2);
    float stream = abs(atan(uv.y, uv.x - uPoleDist) - atan(uv.y, uv.x + uPoleDist));
    
    float field = sin(stream * uFieldDensity + t * uPulseRate) * 0.5 + 0.5;
    float arc = smoothstep(0.05, 0.0, abs(fract(stream * uFieldDensity / 6.2831853 - t * 0.2) - 0.5));
    
    float audioMod = shapeAudio(uAudioLow);
    vec3 col = vec3(0.0, 0.7, 1.0) * field * arc * uGlow * (1.0 + audioMod);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
