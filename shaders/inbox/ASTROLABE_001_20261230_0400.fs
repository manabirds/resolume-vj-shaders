/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Calibrated brass-glow celestial rings tilt on independent axes around an empty focal center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float theta = atan(uv.y, uv.x);
    
    float ring1 = abs(r - 0.55);
    float ring2 = abs(r - 0.70);
    float ring3 = abs(r - 0.85);
    
    float ticks = abs(sin(theta * 24.0 + t));
    ticks = smoothstep(0.1, 0.0, ticks);
    
    float g1 = smoothstep(0.02, 0.0, ring1) * (0.5 + ticks * 0.5);
    float g2 = smoothstep(0.02, 0.0, ring2);
    float g3 = smoothstep(0.02, 0.0, ring3);
    
    vec3 col = vec3(1.0, 0.8, 0.3) * g1 + vec3(0.9, 0.5, 0.2) * g2 + vec3(0.3, 0.7, 1.0) * g3;
    col *= uGlow * uExposure;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
