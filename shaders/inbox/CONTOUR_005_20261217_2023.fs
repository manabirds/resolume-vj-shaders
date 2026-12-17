/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float noise(vec2 p) {
    return sin(p.x) * cos(p.y);
}

float fbm(vec2 p, float t) {
    mat2 m = mat2(0.8, 0.6, -0.6, 0.8);
    vec2 tVec = vec2(cos(t), sin(t));
    float f = 0.0;
    f += 0.5000 * noise(p + tVec); p = m * p * 2.02;
    f += 0.2500 * noise(p - tVec); p = m * p * 2.03;
    f += 0.1250 * noise(p + tVec); p = m * p * 2.01;
    return f * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    uv.y /= (1.0 - uv.y * uTilt);
    vec2 st = uv * uScale;
    
    float h = fbm(st, t);
    float val = h * uLevels;
    float fw = max(fwidth(val), 0.0001);
    float line = abs(fract(val) - 0.5) / fw;
    float contour = clamp(1.0 - line, 0.0, 1.0);
    
    float audio = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    vec3 lowColor = vec3(0.0, 0.8, 1.0);
    vec3 highColor = vec3(1.0, 0.8, 0.2);
    vec3 col = mix(lowColor, highColor, h) * contour * (1.5 + audio * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
