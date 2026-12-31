/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp counter-rotating sacred star-polygon wireframes orbit a guaranteed pitch-black central aperture, firing sharp vertex-to-vertex light traces along crisp outer geometric chords.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 6.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed * 0.4, 8.0) * 0.78539816;
    
    float bass = shapeAudio(audioBass);
    float high = shapeAudio(audioHigh);
    
    float vN = floor(uVertices);
    float dTheta = 6.2831853 / vN;
    th = mod(th + t, 6.2831853);
    float sector = floor(th / dTheta);
    float localTh = mod(th, dTheta) - dTheta * 0.5;
    
    float chordDist = abs(localTh) * r;
    float lattice = smoothstep(0.015, 0.0, abs(chordDist - 0.12 * (1.0 + 0.3 * bass)));
    
    float ring1 = smoothstep(0.008, 0.0, abs(r - (0.45 + 0.05 * sin(t * 2.0))));
    float ring2 = smoothstep(0.008, 0.0, abs(r - (0.70 + 0.08 * cos(t))));
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.8, 1.0) * lattice * uGlow;
    col += vec3(0.8, 0.9, 1.0) * (ring1 + ring2) * (1.0 + high);
    
    // Center aperture safe zone
    float aperture = smoothstep(uCenterGap - 0.05, uCenterGap, r);
    col *= aperture;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
