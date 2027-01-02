/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged electric plasma arcs whip radially out from a glowing focal hub toward a translucent spherical boundary, detaching and re-snapping wildly with hot contact flares surrounded by pure black emptiness.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.785398, 6.2831853);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float high = shapeAudio(uAudioHigh);
    float arcNoise = sin(theta * uArcCount + t * 3.0 + sin(r * 10.0 - t * 5.0) * uTurbulence);
    float plasma = smoothstep(0.7, 1.0, abs(arcNoise)) * smoothstep(uRadius, 0.0, r);
    
    vec3 col = vec3(0.0);
    if (r < uRadius) {
        col = vec3(0.2, 0.7, 1.0) * plasma * (1.0 + high * 2.0);
        col += vec3(0.8, 0.2, 0.9) * (0.05 / (r + 0.05));
    }
    
    col = acesApprox(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
