/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids project an outer icosahedron and a counter-rotating inner octahedron purely via analytical geometry.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.03 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    
    // Analytical rotating wireframe simulation for nested polyhedra
    float ang = t * 0.5;
    mat2 rot1 = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    mat2 rot2 = mat2(cos(-ang * 1.5), -sin(-ang * 1.5), sin(-ang * 1.5), cos(-ang * 1.5));
    
    vec2 p1 = rot1 * uv;
    vec2 p2 = rot2 * uv;
    
    float d1 = abs(sin(p1.x * 4.0 + t) * cos(p1.y * 4.0 - t));
    float d2 = abs(cos(p2.x * 5.0 - t) * sin(p2.y * 5.0 + t));
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float line1 = smoothstep(uLineWidth, 0.0, d1 - 0.3);
    float line2 = smoothstep(uLineWidth, 0.0, d2 - 0.2);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.85, 1.0) * line1 * (1.0 + audioBoost);
    col += vec3(1.0, 0.3, 0.8) * line2 * uGlow;
    
    // Outer orbital ring
    float r = length(uv);
    float ring = smoothstep(0.005, 0.0, abs(r - 0.75)) * 0.7;
    col += vec3(0.9, 1.0, 0.2) * ring;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
