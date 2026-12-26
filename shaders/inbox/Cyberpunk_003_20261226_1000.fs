/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Towering octagonal festival truss frames and sweeping overhead laser fans surge past pulsing chevron floor bars along a high-impact mainstage runway over deep black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    float aHigh = shapeAudio(uAudioHigh);
    
    vec2 p = uv * uScale;
    p.y += t * 2.0;
    vec2 gv = fract(p) - 0.5;
    
    float runway = smoothstep(0.4, 0.38, abs(uv.x) * (1.0 + 0.2 * sin(uv.y * 2.0 + t)));
    float gridLines = smoothstep(0.08, 0.0, abs(gv.x)) + smoothstep(0.08, 0.0, abs(gv.y));
    
    float laser = abs(sin(uv.x * 12.0 + t * 3.0)) * exp(-abs(uv.y) * 2.0);
    
    col += runway * vec3(0.05, 0.1, 0.3);
    col += gridLines * runway * vec3(0.0, 0.9, 1.0) * uGlow * (1.0 + 2.0 * aLow);
    col += laser * vec3(1.0, 0.2, 0.6) * uGlow * (1.0 + 2.0 * aHigh);
    
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
