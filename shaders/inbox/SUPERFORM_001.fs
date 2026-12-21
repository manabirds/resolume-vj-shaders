/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Gielis Superformula geometric emblem with concentric contours.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 15.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float mVal = uLobes;
    float superR = pow(abs(cos(mVal * theta * 0.25)), 2.0) + pow(abs(sin(mVal * theta * 0.25)), 2.0);
    superR = pow(max(superR, 1e-4), -1.0);
    
    float contour = abs(fract(r - t + tCircle.x * 0.5) - 0.5);
    float line = smoothstep(0.1 * uGlow, 0.0, contour / (superR + uMorph));
    
    float audioBoost = shapeAudio(uAudioLow);
    vec3 col = vec3(0.0, 0.9, 1.0) * line * (1.0 + audioBoost * 2.0);
    col += vec3(0.6, 0.0, 1.0) * line * 0.6;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
