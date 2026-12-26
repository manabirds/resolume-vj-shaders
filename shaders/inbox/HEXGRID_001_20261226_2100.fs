/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A dense matrix of glowing hexagonal cells transmits expanding rings of blue energy waves that ripple outward across the entire tiled plane.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.6, 8.0);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5;
    vec2 p = uv * uScale;
    vec2 hCoord = vec2(p.x * 1.1547, p.y + p.x * 0.5773);
    vec2 f = fract(hCoord) - 0.5;
    float d = hexDist(f);
    float edge = smoothstep(0.5 - uEdgeWidth, 0.5, d) - smoothstep(0.5, 0.5 + uEdgeWidth, d);
    float wave = sin(length(uv) * 10.0 - t * 6.2831853 + uWaveMode * 5.0);
    float pulse = (edge + wave * 0.2) * (1.0 + audioBoost);
    vec3 col = vec3(0.0, 0.6, 1.0) * max(0.0, pulse);
    col += vec3(0.8, 0.2, 1.0) * pow(max(0.0, edge), 3.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.5, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
