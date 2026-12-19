/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tMod = vec2(cos(t), sin(t));
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float rad = uRadius + audioBoost * 0.05;
    
    theta += uSwirl / max(r, 0.05) - t;
    
    float disk = sin(theta * 6.0 + r * 10.0 - t * 2.0) * 0.5 + 0.5;
    float corona = exp(-abs(r - rad) * uCorona) * (1.0 + audioBoost * 2.0);
    
    vec3 col = vec3(0.0);
    vec3 plasmaCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.7, 0.1), sin(theta + t) * 0.5 + 0.5);
    
    col += plasmaCol * disk * corona * 3.0;
    col += vec3(1.0, 1.0, 1.0) * corona * 0.5;
    
    float horizon = smoothstep(rad, rad + 0.02, r);
    col *= horizon;
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(lumn = max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
