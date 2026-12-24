/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-contrast reactive hexagonal energy grid [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec4 hexCoord(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    vec2 gv = dot(a, a) < dot(b, b) ? a : b;
    vec2 id = uv - gv;
    return vec4(gv.x, gv.y, id.x, id.y);
}

float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float cycle = loopProgress * 6.2831853;
    
    vec4 h = hexCoord(uv * uScale);
    float d = hexDist(h.xy);
    float borderDist = abs(d - 0.5);
    float border = smoothstep(uEdgeWidth, 0.0, borderDist);
    
    float dist = length(h.zw / uScale);
    float scan = sin(h.z * 1.5 + h.w * 0.8 - cycle);
    float radial = sin(dist * 10.0 - cycle);
    float wave = mix(radial, scan, uWaveMode) * 0.5 + 0.5;
    
    float beatFlash = shapeAudio(uAudioMid) * 2.2;
    
    vec3 colCyan = vec3(0.05, 0.9, 1.0);
    vec3 colMagenta = vec3(0.95, 0.15, 0.75);
    vec3 colWhite = vec3(0.9, 0.98, 1.0);
    
    vec3 col = mix(colCyan, colMagenta, wave) * border * 0.9;
    col += colWhite * (border * pow(wave, 4.0) * 1.6 + border * beatFlash);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
