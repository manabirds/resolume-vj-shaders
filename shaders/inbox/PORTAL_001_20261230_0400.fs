/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested heptagonal neon thresholds recede into an infinitely deep, pitch-black optical abyss.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 8; i++) {
        float fi = float(i) / 8.0;
        float scale = exp(-fract(fi - t * 0.2) * 3.0) * (1.0 + audio);
        vec2 p = uv * scale;
        
        float theta = atan(p.y, p.x) + fi * uTwist;
        float r = length(p);
        float an = mod(theta, 6.2831853 / uSides) - 3.14159265 / uSides;
        float d = r * cos(an);
        
        float box = abs(d - 0.4);
        float mask = smoothstep(uFrameWidth, 0.0, box);
        col += mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi) * mask * (1.5 - fi);
    }
    col = col / (1.0 + col);
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
