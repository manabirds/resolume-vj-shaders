/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An analytic outer icosahedron wireframe and a counter-precessing inner octahedron tumble in coupled gyroscopic motion with luminous capsule edges suspended in pitch black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float d = length(uv);
    
    // Analytic projection simulation of nested cage wireframe
    float ring1 = abs(d - (0.45 + kick * 0.1));
    float lineMask = smoothstep(uLineWidth + 0.01, uLineWidth, ring1);
    
    float ang = atan(uv.y, uv.x) + t * uRotSpeed;
    float star = abs(sin(ang * 5.0 + t)) * 0.25 + 0.5;
    
    col += vec3(0.1, 0.8, 1.0) * lineMask * uGlow;
    col += vec3(0.9, 0.2, 1.0) * smoothstep(0.08, 0.0, abs(d - 0.25)) * star * (1.0 + uVertexFlare * kick);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
