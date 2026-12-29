/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal grid with propagating energy waves and audio cell flashes.", "CATEGORIES": [ "HEXGRID", "Overlay", "LED" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 sampleHex(vec2 uv) {
    vec2 p = uv * 1.1547;
    vec2 h = vec2(0.0);
    vec2 a = mod(p, vec2(1.0, 1.0)) - vec2(0.5);
    vec2 b = mod(p + vec2(0.5, 0.5), vec2(1.0, 1.0)) - vec2(0.5);
    return (dot(a, a) < dot(b, b)) ? a : b;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec2 p = uv * uScale;
    vec2 h = sampleHex(p);
    float hexDist = max(dot(abs(h), normalize(vec2(1.0, 1.73205))), abs(h.x));
    
    float edge = smoothstep(uEdgeWidth, 0.0, abs(hexDist - 0.45));
    float aMid = shapeAudio(uAudioMid);
    
    float wave = sin(length(uv) * 6.0 - t * 3.0) * 0.5 + 0.5;
    vec3 col = vec3(0.0, 0.7, 1.0) * edge * (wave + aMid * 1.5);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
