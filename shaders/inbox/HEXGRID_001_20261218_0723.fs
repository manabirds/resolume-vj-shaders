/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec4 hexCoords(vec2 p) {
    vec2 s = vec2(1.0, 1.7320508);
    vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0))/s.xyxy) + 0.5;
    vec4 h = vec4(p - hC.xy*s, p - (hC.zw + 0.5)*s);
    return dot(h.xy, h.xy) < dot(h.zw, h.zw) 
        ? vec4(h.xy, hC.xy) 
        : vec4(h.zw, hC.zw + 9.73);
}

float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec4 h = hexCoords(uv * uScale);
    vec2 p = h.xy;
    vec2 cellId = h.zw;

    float d = hexDist(p);
    float edge = 1.0 - smoothstep(0.5 - uEdgeWidth, 0.5, d);
    float border = smoothstep(0.5 - uEdgeWidth * 2.0, 0.5 - uEdgeWidth, d) * edge;

    float waveRad = sin(length(cellId * 0.3) * 3.0 - loopT * 4.0);
    float waveDiag = sin((cellId.x + cellId.y) * 0.8 - loopT * 4.0);
    float wave = mix(waveRad, waveDiag, uWaveMode) * 0.5 + 0.5;

    float midKick = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    float cellPulse = pow(sin(dot(cellId, vec2(12.9898, 78.233)) + loopT * 2.0) * 0.5 + 0.5, 6.0) * midKick * 2.0;

    vec3 colA = vec3(0.0, 0.9, 1.0);
    vec3 colB = vec3(1.0, 0.1, 0.7);
    vec3 col = mix(colA, colB, sin(cellId.x * 0.5 + loopT) * 0.5 + 0.5);

    col *= (border * 2.5 * wave + cellPulse * (1.0 - border * 0.5));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
