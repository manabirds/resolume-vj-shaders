/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking decagram polygon strands spin outward to frame a pristine central logo sanctuary.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 10.0, "MIN": 6.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float theta = atan(uv.y, uv.x) + t * 0.2;
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float vCount = floor(uVertices);
    float aSeg = 6.2831853 / vCount;
    float an = mod(theta, aSeg) - aSeg * 0.5;
    float d = r * cos(an);
    
    float ring = abs(sin(r * uScale * 10.0 - t * 2.0 + audioLow * 4.0));
    float star = smoothstep(0.03, 0.0, abs(d - 0.5 + 0.1 * sin(theta * uChordStep + t)));
    
    vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.4, 1.0), r) * star * (uGlow + audioHigh);
    col += vec3(0.1, 0.5, 0.9) * ring * (0.5 + audioLow);
    col = col / (1.0 + col);
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
