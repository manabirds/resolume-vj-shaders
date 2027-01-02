/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A supermassive black hole event horizon warps background light across an iridescent accretion disk, radiating a brilliant coronal flare into the surrounding space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uRadius) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float swirlTheta = theta + uSwirl / max(r, 0.05) - t;
    
    float disk = sin(swirlTheta * 8.0 + r * 20.0);
    float corona = exp(-abs(r - uRadius) * uCorona) * (1.0 + 3.0 * audioMod);
    
    vec3 col = mix(vec3(1.0, 0.6, 0.1), vec3(0.0, 0.8, 1.0), abs(disk)) * corona;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
