/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "CATEGORIES": [ "HEXGRID", "Overlay" ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal grid with energy waves.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec2 sampleHex2(vec2 uv) {
    vec2 p = uv * uScale;
    vec2 h = vec2(1.0, 1.7320508);
    vec2 a = mod(p, h) - h * 0.5;
    vec2 b = mod(p - h * 0.5, h) - h * 0.5;
    return length(a) < length(b) ? a : b;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 h = sampleHex2(uv);
    float hexDist = max(dot(abs(h), normalize(vec2(1.0, 1.73205))), abs(h.x));
    float edge = smoothstep(uEdgeWidth, uEdgeWidth - 0.01, hexDist);
    
    float angle = atan(uv.y, uv.x);
    float wave = sin(angle * 6.0 - t * 2.0 + uWaveMode * 6.28) * 0.5 + 0.5;
    wave += audio * 0.6;
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.9, 1.0) * edge * wave * 1.5;
    col += vec3(1.0, 0.3, 0.8) * edge * (1.0 - wave) * 1.0;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
