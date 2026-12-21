/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black hole eclipse accretion disk and corona flare.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float eventHorizon = smoothstep(uRadius, uRadius + 0.02, r);
    
    float swirlTheta = theta + uSwirl / max(r, 0.05) - t * 2.0 + tCircle.x;
    float diskNoise = sin(swirlTheta * 8.0 + r * 15.0);
    
    float coronaFalloff = exp(-abs(r - uRadius) * uCorona);
    float audioBoost = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    if (eventHorizon > 0.0) {
        vec3 plasma = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.7, 0.1), abs(diskNoise));
        col = plasma * (coronaFalloff + audioBoost * 2.0) * (1.5 / (r + 0.1));
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
