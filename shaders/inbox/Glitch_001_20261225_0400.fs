/*{ "ISFVSN": "2.0", "CATEGORIES": [ "Glitch" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float noise(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float slice = floor(uv.y * 20.0 + t * 5.0);
    float glitchOffset = (noise(vec2(slice, t)) - 0.5) * 0.1 * uIntensity * (1.0 + audio);
    
    vec2 rUV = uv + vec2(glitchOffset + 0.005, 0.0);
    vec2 gUV = uv + vec2(glitchOffset, 0.0);
    vec2 bUV = uv + vec2(glitchOffset - 0.005, 0.0);
    
    float r = step(0.9, noise(rUV * 10.0 + t));
    float g = step(0.85, noise(gUV * 15.0 - t));
    float b = step(0.92, noise(bUV * 8.0 + t));
    
    vec3 col = vec3(r, g, b) * uIntensity;
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
