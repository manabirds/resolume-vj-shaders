/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec4 hexCoords(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    vec2 gv = length(a) < length(b) ? a : b;
    vec2 id = uv - gv;
    return vec4(gv, id);
}

float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float ang = loopProgress * 6.2831853;
    vec2 tCircle = vec2(cos(ang), sin(ang));
    
    vec4 hc = hexCoords(uv * uScale);
    float d = hexDist(hc.xy);
    float edge = smoothstep(0.5 - uEdgeWidth, 0.5, d);
    
    float distFromCenter = length(hc.zw);
    float diagDist = hc.z + hc.w;
    
    float radialWave = sin(distFromCenter * 1.5 - ang * 3.0);
    float scanWave = sin(diagDist * 1.0 - ang * 4.0);
    float wave = mix(radialWave, scanWave, uWaveMode) * 0.5 + 0.5;
    
    float audioFlash = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 2.0;
    wave += audioFlash;
    
    vec3 cyan = vec3(0.0, 0.8, 1.0);
    vec3 iceBlue = vec3(0.4, 0.6, 1.0);
    vec3 magenta = vec3(1.0, 0.1, 0.6);
    
    vec3 waveColor = mix(cyan, mix(iceBlue, magenta, wave), sin(ang + distFromCenter * 0.2) * 0.5 + 0.5);
    vec3 col = waveColor * edge * wave;
    
    // Inner cell pulse
    float centerGlow = (1.0 - smoothstep(0.0, 0.45, d)) * wave * 0.3;
    col += waveColor * centerGlow;
    
    // Black floor clipping
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    if (hueShift > 0.01) {
        col = mix(col, col.gbr, hueShift);
    }
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
