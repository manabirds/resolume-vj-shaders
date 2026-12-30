/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A CRT vector oscilloscope ring morphs smoothly between a circle and a curved star, preserving a dark center. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float pts = floor(uPoints);
    float starMod = cos(theta * pts + t) * 0.15 * uMorph;
    float radiusTarget = uCenterGap + 0.15 + starMod;
    
    float ringDist = abs(r - radiusTarget);
    float fw = fwidth(ringDist);
    float trace = smoothstep(fw * 2.0, 0.0, ringDist);
    
    vec3 col = vec3(1.0, 0.7, 0.3) * trace * uGlow;
    col += vec3(0.1, 0.8, 1.0) * trace * 0.5;
    
    if (r < uCenterGap) {
        col = vec3(0.0);
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
