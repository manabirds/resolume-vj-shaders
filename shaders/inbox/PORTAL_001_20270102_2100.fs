/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An infinite-mirror polygonal neon portal tunnels endlessly into the distance, twisting with each recursive frame iteration to create a hypnotic depth vortex. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 12.0 - t * 0.2) * 3.0);
        
        float theta = atan(uv.y, uv.x) + fi * uTwist;
        float r = length(uv) / scale;
        
        float d = abs(cos(theta * 0.5 * uSides) * r - 0.5);
        float frame = smoothstep(uFrameWidth, 0.0, d);
        
        vec3 tint = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / 12.0);
        col += tint * frame * scale * (1.0 + 2.0 * audioMod);
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
