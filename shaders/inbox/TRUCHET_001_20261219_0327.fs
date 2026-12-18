/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 drawTruchet(vec2 uv, float scale, float tSec, float audioBoost) {
    vec2 st = uv * scale;
    vec2 id = floor(st);
    vec2 gv = fract(st);
    
    float n = hash21(id);
    if (n < 0.5) gv.x = 1.0 - gv.x;
    
    vec2 p1 = gv;
    vec2 p2 = gv - 1.0;
    float d1 = abs(length(p1) - 0.5);
    float d2 = abs(length(p2) - 0.5);
    float d = min(d1, d2);
    
    float a1 = atan(p1.y, p1.x);
    float a2 = atan(p2.y, p2.x);
    float angle = (d1 < d2) ? a1 : a2;
    
    vec2 circleTime = vec2(cos(tSec), sin(tSec));
    float pulse = 0.5 + 0.5 * sin(angle * 4.0 + circleTime.x * 6.28318 + circleTime.y * 3.14159);
    pulse = pow(pulse, 4.0) * (1.0 + audioBoost * 2.0);
    
    float line = smoothstep(uLineWidth, uLineWidth - 0.015, d);
    float glow = exp(-d * 25.0) * glowIntensity;
    
    float baseHue = fract(n * 0.3 + hueShift + circleTime.x * 0.1);
    vec3 color = hsv2rgb(vec3(baseHue, 0.8, 1.0));
    
    return color * (line + glow * pulse);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float tSec = loopProgress * 6.2831853;
    
    float audioShape = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    vec3 col = drawTruchet(uv, uScale, tSec, audioShape);
    if (uMultiScale > 0.01) {
        vec3 col2 = drawTruchet(uv + 0.1, uScale * 2.0, tSec * 1.5, audioShape);
        col = mix(col, col + col2, uMultiScale);
    }
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma) * luma;
    col = clamp(col, 0.0, 1.0);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
