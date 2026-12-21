/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal grid with propagating energy waves.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    vec2 q = vec2(p.x * 1.5, p.x * 0.866 + p.y * 1.732);
    vec2 id = floor(q);
    
    float audioBoost = shapeAudio(uAudioMid);
    float rHex = length(uv);
    float wave = sin(rHex * 10.0 - t * 4.0 + tCircle.x * 2.0);
    
    float hexDist = max(abs(p.x), abs(p.x * 0.5 + p.y * 0.866));
    float border = smoothstep(uEdgeWidth, uEdgeWidth + 0.02, abs(fract(hexDist) - 0.5));
    
    vec3 col = vec3(0.0, 0.9, 1.0) * (1.0 - border) * (1.0 + wave + audioBoost * 2.0);
    col += vec3(1.0, 0.0, 0.8) * audioBoost * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
