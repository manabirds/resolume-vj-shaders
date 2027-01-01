/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An oblique edge-on shadow disk shears across a razor-thin lensed photon rim, igniting drifting diamond-ring prominence beads and slender asymmetric coronal streamers over vast pitch blackness.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float shadow = smoothstep(uRadius, uRadius + 0.02, r);
    float lensedR = r + 0.05 / max(r - uRadius + 0.02, 0.01);
    float swirlAngle = theta + uSwirl / max(r, 0.05) - t;
    
    vec2 p = vec2(cos(swirlAngle), sin(swirlAngle)) * lensedR;
    float fbm = sin(p.x * 12.0 + t) * cos(p.y * 12.0 - t);
    
    float coronaFalloff = exp(-abs(r - uRadius) * uCorona);
    float audioBoost = 1.0 + shapeAudio(uAudioLow) * 2.5;
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.8, 1.0);
    vec3 gold = vec3(1.0, 0.7, 0.2);
    vec3 white = vec3(1.0);
    
    float diskMask = smoothstep(uRadius - 0.02, uRadius + 0.05, r) * smoothstep(uRadius + 0.4, uRadius + 0.1, r);
    col += (cyan * fbm + gold) * diskMask * coronaFalloff * audioBoost;
    
    float photonRing = exp(-abs(r - uRadius - 0.01) * 60.0);
    col += white * photonRing * (1.0 + shapeAudio(uAudioLow) * 3.0);
    
    col *= shadow;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
