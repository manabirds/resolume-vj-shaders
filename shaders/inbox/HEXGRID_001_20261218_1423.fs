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
vec4 hexCoords(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    vec2 gv = dot(a, a) < dot(b, b) ? a : b;
    vec2 id = uv - gv;
    return vec4(gv, id);
}

float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec4 h = hexCoords(uv * uScale);
    vec2 localP = h.xy;
    vec2 cellId = h.zw;

    float d = hexDist(localP);
    float edge = 1.0 - smoothstep(0.5 - uEdgeWidth, 0.5, d);
    float border = smoothstep(0.5 - uEdgeWidth * 2.0, 0.5 - uEdgeWidth, d) * edge;

    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float radialDist = length(cellId);
    float diagDist = (cellId.x + cellId.y) * 0.5;
    float waveCoord = mix(radialDist, diagDist, uWaveMode);
    float wave = sin(waveCoord * 1.5 - t * 2.0);
    wave = pow(0.5 + 0.5 * wave, 3.0);

    float flash = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * 0.6;
    float cellAct = clamp(wave + flash + beat, 0.0, 2.0);

    vec3 cCyan = vec3(0.0, 0.9, 1.0);
    vec3 cMagenta = vec3(1.0, 0.1, 0.8);
    vec3 cIce = vec3(0.6, 0.85, 1.0);
    vec3 colWave = mix(cCyan, cMagenta, 0.5 + 0.5 * sin(waveCoord * 2.0 + t));
    colWave = mix(colWave, cIce, cellAct * 0.5);

    vec3 col = border * colWave * (1.2 + cellAct);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
